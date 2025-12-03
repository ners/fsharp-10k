namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5103 = Foo of Foo5102 | Bar

[<RequireQualifiedAccess>]
module Foo5103 =
    let foo: Foo5103 = Foo5103.Foo Foo5102.foo
