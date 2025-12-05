namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo613 =
    | Foo of Foo612
    | Bar

[<RequireQualifiedAccess>]
module Foo613 =
    let foo: Foo613 = Foo613.Foo Foo612.foo

    let tryGetFoo (foo: Foo613) : Foo612 option =
        match foo with
        | Foo613.Foo foo -> Some foo
        | Foo613.Bar -> None
