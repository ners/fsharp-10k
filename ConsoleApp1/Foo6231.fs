namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6231 = Foo of Foo6230 | Bar

[<RequireQualifiedAccess>]
module Foo6231 =
    let foo: Foo6231 = Foo6231.Foo Foo6230.foo
