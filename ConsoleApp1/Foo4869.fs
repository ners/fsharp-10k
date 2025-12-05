namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4869 =
    | Foo of Foo4868
    | Bar

[<RequireQualifiedAccess>]
module Foo4869 =
    let foo: Foo4869 = Foo4869.Foo Foo4868.foo

    let tryGetFoo (foo: Foo4869) : Foo4868 option =
        match foo with
        | Foo4869.Foo foo -> Some foo
        | Foo4869.Bar -> None
