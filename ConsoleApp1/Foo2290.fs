namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2290 =
    | Foo of Foo2289
    | Bar

[<RequireQualifiedAccess>]
module Foo2290 =
    let foo: Foo2290 = Foo2290.Foo Foo2289.foo

    let tryGetFoo (foo: Foo2290) : Foo2289 option =
        match foo with
        | Foo2290.Foo foo -> Some foo
        | Foo2290.Bar -> None
