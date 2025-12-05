namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2291 =
    | Foo of Foo2290
    | Bar

[<RequireQualifiedAccess>]
module Foo2291 =
    let foo: Foo2291 = Foo2291.Foo Foo2290.foo

    let tryGetFoo (foo: Foo2291) : Foo2290 option =
        match foo with
        | Foo2291.Foo foo -> Some foo
        | Foo2291.Bar -> None
