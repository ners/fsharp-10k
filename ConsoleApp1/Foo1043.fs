namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1043 =
    | Foo of Foo1042
    | Bar

[<RequireQualifiedAccess>]
module Foo1043 =
    let foo: Foo1043 = Foo1043.Foo Foo1042.foo

    let tryGetFoo (foo: Foo1043) : Foo1042 option =
        match foo with
        | Foo1043.Foo foo -> Some foo
        | Foo1043.Bar -> None
