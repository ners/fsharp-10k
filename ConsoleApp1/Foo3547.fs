namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3547 =
    | Foo of Foo3546
    | Bar

[<RequireQualifiedAccess>]
module Foo3547 =
    let foo: Foo3547 = Foo3547.Foo Foo3546.foo

    let tryGetFoo (foo: Foo3547) : Foo3546 option =
        match foo with
        | Foo3547.Foo foo -> Some foo
        | Foo3547.Bar -> None
