namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8769 = Foo of Foo8768 | Bar

[<RequireQualifiedAccess>]
module Foo8769 =
    let foo: Foo8769 = Foo8769.Foo Foo8768.foo
