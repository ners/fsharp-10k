namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6525 =
    | Foo of Foo6524
    | Bar

[<RequireQualifiedAccess>]
module Foo6525 =
    let foo: Foo6525 = Foo6525.Foo Foo6524.foo

    let tryGetFoo (foo: Foo6525) : Foo6524 option =
        match foo with
        | Foo6525.Foo foo -> Some foo
        | Foo6525.Bar -> None
