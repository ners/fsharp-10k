namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4800 =
    | Foo of Foo4799
    | Bar

[<RequireQualifiedAccess>]
module Foo4800 =
    let foo: Foo4800 = Foo4800.Foo Foo4799.foo

    let tryGetFoo (foo: Foo4800) : Foo4799 option =
        match foo with
        | Foo4800.Foo foo -> Some foo
        | Foo4800.Bar -> None
