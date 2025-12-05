namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8690 =
    | Foo of Foo8689
    | Bar

[<RequireQualifiedAccess>]
module Foo8690 =
    let foo: Foo8690 = Foo8690.Foo Foo8689.foo

    let tryGetFoo (foo: Foo8690) : Foo8689 option =
        match foo with
        | Foo8690.Foo foo -> Some foo
        | Foo8690.Bar -> None
