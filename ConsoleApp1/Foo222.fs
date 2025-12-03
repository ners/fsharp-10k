namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo222 = Foo of Foo221 | Bar

[<RequireQualifiedAccess>]
module Foo222 =
    let foo: Foo222 = Foo222.Foo Foo221.foo
