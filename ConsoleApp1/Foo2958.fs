namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2958 =
    | Foo of Foo2957
    | Bar

[<RequireQualifiedAccess>]
module Foo2958 =
    let foo: Foo2958 = Foo2958.Foo Foo2957.foo

    let tryGetFoo (foo: Foo2958) : Foo2957 option =
        match foo with
        | Foo2958.Foo foo -> Some foo
        | Foo2958.Bar -> None
