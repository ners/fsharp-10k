namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8772 =
    | Foo of Foo8771
    | Bar

[<RequireQualifiedAccess>]
module Foo8772 =
    let foo: Foo8772 = Foo8772.Foo Foo8771.foo

    let tryGetFoo (foo: Foo8772) : Foo8771 option =
        match foo with
        | Foo8772.Foo foo -> Some foo
        | Foo8772.Bar -> None
