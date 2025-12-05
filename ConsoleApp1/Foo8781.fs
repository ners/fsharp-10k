namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8781 =
    | Foo of Foo8780
    | Bar

[<RequireQualifiedAccess>]
module Foo8781 =
    let foo: Foo8781 = Foo8781.Foo Foo8780.foo

    let tryGetFoo (foo: Foo8781) : Foo8780 option =
        match foo with
        | Foo8781.Foo foo -> Some foo
        | Foo8781.Bar -> None
