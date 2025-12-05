namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8383 =
    | Foo of Foo8382
    | Bar

[<RequireQualifiedAccess>]
module Foo8383 =
    let foo: Foo8383 = Foo8383.Foo Foo8382.foo

    let tryGetFoo (foo: Foo8383) : Foo8382 option =
        match foo with
        | Foo8383.Foo foo -> Some foo
        | Foo8383.Bar -> None
