namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4825 =
    | Foo of Foo4824
    | Bar

[<RequireQualifiedAccess>]
module Foo4825 =
    let foo: Foo4825 = Foo4825.Foo Foo4824.foo

    let tryGetFoo (foo: Foo4825) : Foo4824 option =
        match foo with
        | Foo4825.Foo foo -> Some foo
        | Foo4825.Bar -> None
