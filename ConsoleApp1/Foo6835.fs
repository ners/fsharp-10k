namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6835 =
    | Foo of Foo6834
    | Bar

[<RequireQualifiedAccess>]
module Foo6835 =
    let foo: Foo6835 = Foo6835.Foo Foo6834.foo

    let tryGetFoo (foo: Foo6835) : Foo6834 option =
        match foo with
        | Foo6835.Foo foo -> Some foo
        | Foo6835.Bar -> None
