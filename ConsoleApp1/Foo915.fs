namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo915 =
    | Foo of Foo914
    | Bar

[<RequireQualifiedAccess>]
module Foo915 =
    let foo: Foo915 = Foo915.Foo Foo914.foo

    let tryGetFoo (foo: Foo915) : Foo914 option =
        match foo with
        | Foo915.Foo foo -> Some foo
        | Foo915.Bar -> None
