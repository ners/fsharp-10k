namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2035 =
    | Foo of Foo2034
    | Bar

[<RequireQualifiedAccess>]
module Foo2035 =
    let foo: Foo2035 = Foo2035.Foo Foo2034.foo

    let tryGetFoo (foo: Foo2035) : Foo2034 option =
        match foo with
        | Foo2035.Foo foo -> Some foo
        | Foo2035.Bar -> None
