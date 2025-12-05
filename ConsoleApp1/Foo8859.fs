namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8859 =
    | Foo of Foo8858
    | Bar

[<RequireQualifiedAccess>]
module Foo8859 =
    let foo: Foo8859 = Foo8859.Foo Foo8858.foo

    let tryGetFoo (foo: Foo8859) : Foo8858 option =
        match foo with
        | Foo8859.Foo foo -> Some foo
        | Foo8859.Bar -> None
