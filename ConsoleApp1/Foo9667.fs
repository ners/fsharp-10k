namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9667 =
    | Foo of Foo9666
    | Bar

[<RequireQualifiedAccess>]
module Foo9667 =
    let foo: Foo9667 = Foo9667.Foo Foo9666.foo

    let tryGetFoo (foo: Foo9667) : Foo9666 option =
        match foo with
        | Foo9667.Foo foo -> Some foo
        | Foo9667.Bar -> None
