namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8750 =
    | Foo of Foo8749
    | Bar

[<RequireQualifiedAccess>]
module Foo8750 =
    let foo: Foo8750 = Foo8750.Foo Foo8749.foo

    let tryGetFoo (foo: Foo8750) : Foo8749 option =
        match foo with
        | Foo8750.Foo foo -> Some foo
        | Foo8750.Bar -> None
