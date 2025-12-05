namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8671 =
    | Foo of Foo8670
    | Bar

[<RequireQualifiedAccess>]
module Foo8671 =
    let foo: Foo8671 = Foo8671.Foo Foo8670.foo

    let tryGetFoo (foo: Foo8671) : Foo8670 option =
        match foo with
        | Foo8671.Foo foo -> Some foo
        | Foo8671.Bar -> None
