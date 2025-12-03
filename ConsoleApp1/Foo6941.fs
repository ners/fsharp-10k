namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6941 = Foo of Foo6940 | Bar

[<RequireQualifiedAccess>]
module Foo6941 =
    let foo: Foo6941 = Foo6941.Foo Foo6940.foo
