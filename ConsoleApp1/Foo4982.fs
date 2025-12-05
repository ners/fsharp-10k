namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4982 =
    | Foo of Foo4981
    | Bar

[<RequireQualifiedAccess>]
module Foo4982 =
    let foo: Foo4982 = Foo4982.Foo Foo4981.foo

    let tryGetFoo (foo: Foo4982) : Foo4981 option =
        match foo with
        | Foo4982.Foo foo -> Some foo
        | Foo4982.Bar -> None
