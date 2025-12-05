namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo67 =
    | Foo of Foo66
    | Bar

[<RequireQualifiedAccess>]
module Foo67 =
    let foo: Foo67 = Foo67.Foo Foo66.foo

    let tryGetFoo (foo: Foo67) : Foo66 option =
        match foo with
        | Foo67.Foo foo -> Some foo
        | Foo67.Bar -> None
