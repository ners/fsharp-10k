namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2310 =
    | Foo of Foo2309
    | Bar

[<RequireQualifiedAccess>]
module Foo2310 =
    let foo: Foo2310 = Foo2310.Foo Foo2309.foo

    let tryGetFoo (foo: Foo2310) : Foo2309 option =
        match foo with
        | Foo2310.Foo foo -> Some foo
        | Foo2310.Bar -> None
