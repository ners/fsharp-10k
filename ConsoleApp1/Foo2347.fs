namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2347 =
    | Foo of Foo2346
    | Bar

[<RequireQualifiedAccess>]
module Foo2347 =
    let foo: Foo2347 = Foo2347.Foo Foo2346.foo

    let tryGetFoo (foo: Foo2347) : Foo2346 option =
        match foo with
        | Foo2347.Foo foo -> Some foo
        | Foo2347.Bar -> None
