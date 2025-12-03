namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4540 = Foo of Foo4539 | Bar

[<RequireQualifiedAccess>]
module Foo4540 =
    let foo: Foo4540 = Foo4540.Foo Foo4539.foo
