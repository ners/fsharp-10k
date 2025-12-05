namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8502 =
    | Foo of Foo8501
    | Bar

[<RequireQualifiedAccess>]
module Foo8502 =
    let foo: Foo8502 = Foo8502.Foo Foo8501.foo

    let tryGetFoo (foo: Foo8502) : Foo8501 option =
        match foo with
        | Foo8502.Foo foo -> Some foo
        | Foo8502.Bar -> None
