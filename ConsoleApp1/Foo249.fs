namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo249 =
    | Foo of Foo248
    | Bar

[<RequireQualifiedAccess>]
module Foo249 =
    let foo: Foo249 = Foo249.Foo Foo248.foo

    let tryGetFoo (foo: Foo249) : Foo248 option =
        match foo with
        | Foo249.Foo foo -> Some foo
        | Foo249.Bar -> None
