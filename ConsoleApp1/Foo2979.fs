namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2979 =
    | Foo of Foo2978
    | Bar

[<RequireQualifiedAccess>]
module Foo2979 =
    let foo: Foo2979 = Foo2979.Foo Foo2978.foo

    let tryGetFoo (foo: Foo2979) : Foo2978 option =
        match foo with
        | Foo2979.Foo foo -> Some foo
        | Foo2979.Bar -> None
