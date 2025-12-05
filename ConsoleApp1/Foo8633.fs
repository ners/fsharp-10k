namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8633 =
    | Foo of Foo8632
    | Bar

[<RequireQualifiedAccess>]
module Foo8633 =
    let foo: Foo8633 = Foo8633.Foo Foo8632.foo

    let tryGetFoo (foo: Foo8633) : Foo8632 option =
        match foo with
        | Foo8633.Foo foo -> Some foo
        | Foo8633.Bar -> None
