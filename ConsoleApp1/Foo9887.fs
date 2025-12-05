namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9887 =
    | Foo of Foo9886
    | Bar

[<RequireQualifiedAccess>]
module Foo9887 =
    let foo: Foo9887 = Foo9887.Foo Foo9886.foo

    let tryGetFoo (foo: Foo9887) : Foo9886 option =
        match foo with
        | Foo9887.Foo foo -> Some foo
        | Foo9887.Bar -> None
