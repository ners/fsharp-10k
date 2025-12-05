namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8850 =
    | Foo of Foo8849
    | Bar

[<RequireQualifiedAccess>]
module Foo8850 =
    let foo: Foo8850 = Foo8850.Foo Foo8849.foo

    let tryGetFoo (foo: Foo8850) : Foo8849 option =
        match foo with
        | Foo8850.Foo foo -> Some foo
        | Foo8850.Bar -> None
