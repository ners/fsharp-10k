namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6399 =
    | Foo of Foo6398
    | Bar

[<RequireQualifiedAccess>]
module Foo6399 =
    let foo: Foo6399 = Foo6399.Foo Foo6398.foo

    let tryGetFoo (foo: Foo6399) : Foo6398 option =
        match foo with
        | Foo6399.Foo foo -> Some foo
        | Foo6399.Bar -> None
