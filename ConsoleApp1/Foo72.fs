namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo72 =
    | Foo of Foo71
    | Bar

[<RequireQualifiedAccess>]
module Foo72 =
    let foo: Foo72 = Foo72.Foo Foo71.foo

    let tryGetFoo (foo: Foo72) : Foo71 option =
        match foo with
        | Foo72.Foo foo -> Some foo
        | Foo72.Bar -> None
