namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo71 =
    | Foo of Foo70
    | Bar

[<RequireQualifiedAccess>]
module Foo71 =
    let foo: Foo71 = Foo71.Foo Foo70.foo

    let tryGetFoo (foo: Foo71) : Foo70 option =
        match foo with
        | Foo71.Foo foo -> Some foo
        | Foo71.Bar -> None
