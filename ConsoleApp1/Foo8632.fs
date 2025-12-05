namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8632 =
    | Foo of Foo8631
    | Bar

[<RequireQualifiedAccess>]
module Foo8632 =
    let foo: Foo8632 = Foo8632.Foo Foo8631.foo

    let tryGetFoo (foo: Foo8632) : Foo8631 option =
        match foo with
        | Foo8632.Foo foo -> Some foo
        | Foo8632.Bar -> None
