namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3683 =
    | Foo of Foo3682
    | Bar

[<RequireQualifiedAccess>]
module Foo3683 =
    let foo: Foo3683 = Foo3683.Foo Foo3682.foo

    let tryGetFoo (foo: Foo3683) : Foo3682 option =
        match foo with
        | Foo3683.Foo foo -> Some foo
        | Foo3683.Bar -> None
