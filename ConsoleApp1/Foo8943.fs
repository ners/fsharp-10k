namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8943 =
    | Foo of Foo8942
    | Bar

[<RequireQualifiedAccess>]
module Foo8943 =
    let foo: Foo8943 = Foo8943.Foo Foo8942.foo

    let tryGetFoo (foo: Foo8943) : Foo8942 option =
        match foo with
        | Foo8943.Foo foo -> Some foo
        | Foo8943.Bar -> None
