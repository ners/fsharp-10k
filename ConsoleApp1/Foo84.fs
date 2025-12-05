namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo84 =
    | Foo of Foo83
    | Bar

[<RequireQualifiedAccess>]
module Foo84 =
    let foo: Foo84 = Foo84.Foo Foo83.foo

    let tryGetFoo (foo: Foo84) : Foo83 option =
        match foo with
        | Foo84.Foo foo -> Some foo
        | Foo84.Bar -> None
