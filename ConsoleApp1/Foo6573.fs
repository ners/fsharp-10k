namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6573 =
    | Foo of Foo6572
    | Bar

[<RequireQualifiedAccess>]
module Foo6573 =
    let foo: Foo6573 = Foo6573.Foo Foo6572.foo

    let tryGetFoo (foo: Foo6573) : Foo6572 option =
        match foo with
        | Foo6573.Foo foo -> Some foo
        | Foo6573.Bar -> None
