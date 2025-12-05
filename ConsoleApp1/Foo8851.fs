namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8851 =
    | Foo of Foo8850
    | Bar

[<RequireQualifiedAccess>]
module Foo8851 =
    let foo: Foo8851 = Foo8851.Foo Foo8850.foo

    let tryGetFoo (foo: Foo8851) : Foo8850 option =
        match foo with
        | Foo8851.Foo foo -> Some foo
        | Foo8851.Bar -> None
