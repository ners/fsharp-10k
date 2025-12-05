namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2332 =
    | Foo of Foo2331
    | Bar

[<RequireQualifiedAccess>]
module Foo2332 =
    let foo: Foo2332 = Foo2332.Foo Foo2331.foo

    let tryGetFoo (foo: Foo2332) : Foo2331 option =
        match foo with
        | Foo2332.Foo foo -> Some foo
        | Foo2332.Bar -> None
