namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9886 =
    | Foo of Foo9885
    | Bar

[<RequireQualifiedAccess>]
module Foo9886 =
    let foo: Foo9886 = Foo9886.Foo Foo9885.foo

    let tryGetFoo (foo: Foo9886) : Foo9885 option =
        match foo with
        | Foo9886.Foo foo -> Some foo
        | Foo9886.Bar -> None
