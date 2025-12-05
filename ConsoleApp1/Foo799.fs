namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo799 =
    | Foo of Foo798
    | Bar

[<RequireQualifiedAccess>]
module Foo799 =
    let foo: Foo799 = Foo799.Foo Foo798.foo

    let tryGetFoo (foo: Foo799) : Foo798 option =
        match foo with
        | Foo799.Foo foo -> Some foo
        | Foo799.Bar -> None
