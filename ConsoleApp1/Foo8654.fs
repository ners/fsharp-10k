namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8654 =
    | Foo of Foo8653
    | Bar

[<RequireQualifiedAccess>]
module Foo8654 =
    let foo: Foo8654 = Foo8654.Foo Foo8653.foo

    let tryGetFoo (foo: Foo8654) : Foo8653 option =
        match foo with
        | Foo8654.Foo foo -> Some foo
        | Foo8654.Bar -> None
