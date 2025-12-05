namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8779 =
    | Foo of Foo8778
    | Bar

[<RequireQualifiedAccess>]
module Foo8779 =
    let foo: Foo8779 = Foo8779.Foo Foo8778.foo

    let tryGetFoo (foo: Foo8779) : Foo8778 option =
        match foo with
        | Foo8779.Foo foo -> Some foo
        | Foo8779.Bar -> None
