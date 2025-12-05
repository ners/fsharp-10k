namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2309 =
    | Foo of Foo2308
    | Bar

[<RequireQualifiedAccess>]
module Foo2309 =
    let foo: Foo2309 = Foo2309.Foo Foo2308.foo

    let tryGetFoo (foo: Foo2309) : Foo2308 option =
        match foo with
        | Foo2309.Foo foo -> Some foo
        | Foo2309.Bar -> None
