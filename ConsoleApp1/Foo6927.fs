namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6927 = Foo of Foo6926 | Bar

[<RequireQualifiedAccess>]
module Foo6927 =
    let foo: Foo6927 = Foo6927.Foo Foo6926.foo
