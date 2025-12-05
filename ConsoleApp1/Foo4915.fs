namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4915 =
    | Foo of Foo4914
    | Bar

[<RequireQualifiedAccess>]
module Foo4915 =
    let foo: Foo4915 = Foo4915.Foo Foo4914.foo

    let tryGetFoo (foo: Foo4915) : Foo4914 option =
        match foo with
        | Foo4915.Foo foo -> Some foo
        | Foo4915.Bar -> None
