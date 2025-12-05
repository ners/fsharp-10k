namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo612 =
    | Foo of Foo611
    | Bar

[<RequireQualifiedAccess>]
module Foo612 =
    let foo: Foo612 = Foo612.Foo Foo611.foo

    let tryGetFoo (foo: Foo612) : Foo611 option =
        match foo with
        | Foo612.Foo foo -> Some foo
        | Foo612.Bar -> None
