namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8878 =
    | Foo of Foo8877
    | Bar

[<RequireQualifiedAccess>]
module Foo8878 =
    let foo: Foo8878 = Foo8878.Foo Foo8877.foo

    let tryGetFoo (foo: Foo8878) : Foo8877 option =
        match foo with
        | Foo8878.Foo foo -> Some foo
        | Foo8878.Bar -> None
