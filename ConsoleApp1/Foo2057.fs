namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2057 =
    | Foo of Foo2056
    | Bar

[<RequireQualifiedAccess>]
module Foo2057 =
    let foo: Foo2057 = Foo2057.Foo Foo2056.foo

    let tryGetFoo (foo: Foo2057) : Foo2056 option =
        match foo with
        | Foo2057.Foo foo -> Some foo
        | Foo2057.Bar -> None
