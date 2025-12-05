namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo861 =
    | Foo of Foo860
    | Bar

[<RequireQualifiedAccess>]
module Foo861 =
    let foo: Foo861 = Foo861.Foo Foo860.foo

    let tryGetFoo (foo: Foo861) : Foo860 option =
        match foo with
        | Foo861.Foo foo -> Some foo
        | Foo861.Bar -> None
