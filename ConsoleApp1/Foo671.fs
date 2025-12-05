namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo671 =
    | Foo of Foo670
    | Bar

[<RequireQualifiedAccess>]
module Foo671 =
    let foo: Foo671 = Foo671.Foo Foo670.foo

    let tryGetFoo (foo: Foo671) : Foo670 option =
        match foo with
        | Foo671.Foo foo -> Some foo
        | Foo671.Bar -> None
