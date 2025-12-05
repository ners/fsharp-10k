namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8501 =
    | Foo of Foo8500
    | Bar

[<RequireQualifiedAccess>]
module Foo8501 =
    let foo: Foo8501 = Foo8501.Foo Foo8500.foo

    let tryGetFoo (foo: Foo8501) : Foo8500 option =
        match foo with
        | Foo8501.Foo foo -> Some foo
        | Foo8501.Bar -> None
