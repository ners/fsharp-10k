namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9958 =
    | Foo of Foo9957
    | Bar

[<RequireQualifiedAccess>]
module Foo9958 =
    let foo: Foo9958 = Foo9958.Foo Foo9957.foo

    let tryGetFoo (foo: Foo9958) : Foo9957 option =
        match foo with
        | Foo9958.Foo foo -> Some foo
        | Foo9958.Bar -> None
