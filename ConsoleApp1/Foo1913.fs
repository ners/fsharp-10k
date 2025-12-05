namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1913 =
    | Foo of Foo1912
    | Bar

[<RequireQualifiedAccess>]
module Foo1913 =
    let foo: Foo1913 = Foo1913.Foo Foo1912.foo

    let tryGetFoo (foo: Foo1913) : Foo1912 option =
        match foo with
        | Foo1913.Foo foo -> Some foo
        | Foo1913.Bar -> None
