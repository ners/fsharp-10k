namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo703 =
    | Foo of Foo702
    | Bar

[<RequireQualifiedAccess>]
module Foo703 =
    let foo: Foo703 = Foo703.Foo Foo702.foo

    let tryGetFoo (foo: Foo703) : Foo702 option =
        match foo with
        | Foo703.Foo foo -> Some foo
        | Foo703.Bar -> None
